
public class TweetNode{
    internal int timeStamp; //since they cant be accesed by Twitter externally could use public as well
    internal int val;
    internal TweetNode next;
    public TweetNode(int val,int timeStamp){
        this.val = val;
        this.next = null;
        this.timeStamp = timeStamp;
    }
}
// we need to create thes structures in memory per user when its prompted
// each user will have their own following dicitonary and each of their tweets are 
//going to be created when a tweet is posted
public class Twitter {
    // we need to initialize the twitter object
    // in this we are going to create the instances for some of structures we need
    /*
        we need to have a userId, and tweetId that will be stored in some reference
        dictionary to keep track of the set of tweets per user, tweets are going 
        to be represented as a linkedlist, with the prioirtyQueue that will be used
        for whenver we need to getNewsFeed to get hte highest priority tweets

        for folloing we need to have  a hashset of userids per user so we keep 
        track of unique followers per user1
    */
    // tweetid, timestamp if the tweet
    int time;
    PriorityQueue<TweetNode,int> pq; 
    Dictionary<int,HashSet<int>> following;/// per user other users one instance 
    Dictionary<int,TweetNode> tweets;// per user one istance
    public Twitter() {
        time = 0;
        following = new Dictionary<int, HashSet<int>>();
        tweets = new Dictionary<int,TweetNode>();
    }

    //inside this method we need to create the tweet linked list obj if there isnt anything
    // that exists per that userId
    // have a check for that creation before adding another node in the list
    // we must updae the tweets dictionary if this is the first time for the user
    // userIds hashset needs to add the entry for the user

    public void PostTweet(int userId, int tweetId) {
        time++;
        if(!tweets.ContainsKey(userId)){
            TweetNode head = new TweetNode(tweetId,time);
            tweets.Add(userId,head);
        }
        else{
            TweetNode newTweet = new TweetNode(tweetId,time);
            TweetNode oldHead = tweets[userId];

            newTweet.next = oldHead;
            tweets[userId] = newTweet;
        }
        
    }

    /*
        we need to get a the most recent tweets we can do this by 
        getting the the listNode of tweets for the user, and then
        getting the list of its following as well if they exist
    */
    public List<int> GetNewsFeed(int userId) {
        List<int> feed = new List<int>();
        pq = new PriorityQueue<TweetNode,int>();
        var count = 0;
        // we first check if the user exits
        if(following.ContainsKey(userId) || tweets.ContainsKey(userId)){
            //get usertweets and add them into the priorityQueue
            tweets.TryGetValue(userId,out TweetNode tweetNode);
           if(tweetNode != null) pq.Enqueue(tweetNode, -tweetNode.timeStamp);
            following.TryGetValue(userId, out HashSet<int> followingList);
            // we need to get all of the tweets nodes for each following and append it
            if(followingList != null) {
                foreach(var followingId in followingList){
                tweets.TryGetValue(followingId,out TweetNode followingTweets);
                   if(followingTweets != null) pq.Enqueue(followingTweets,-followingTweets.timeStamp);
                }
            }
           while(pq.Count > 0 && count < 10){
               count++;
               var tweetResult = pq.Dequeue();
               if(tweetResult.next != null) pq.Enqueue(tweetResult.next,-tweetResult.next.timeStamp);//returns a tweetNode
               feed.Add(tweetResult.val); 
            }
            pq.Clear();
        }
        return feed;
    }
    // for following we need to update the following dictionary
    // per user we need the list of their followers, so that we can get the 
    // the their tweets as well.
    public void Follow(int followerId, int followeeId) {
     if(followerId != followeeId){// keep in mind its good to still have gaurd rails
     //for methods that will use the following map, in case follow mutates
        if(!following.ContainsKey(followerId)){
                var followingList = new HashSet<int>();
                followingList.Add(followeeId);
                following.Add(followerId,followingList);
        }
        else{
        following.TryGetValue(followerId, out HashSet<int> followingList);
        followingList.Add(followeeId);
        following[followerId] = followingList;
        }
    
     }
     }  
  //for unfollow  we must check if the followerId key exist in the map
    //then we find it and get tis value and have the followeeId removed from there
    public void Unfollow(int followerId, int followeeId) {
       if(following.ContainsKey(followerId)){
         following.TryGetValue(followerId,out HashSet<int> followingList);
         followingList.Remove(followeeId);
       } 
    }
}
