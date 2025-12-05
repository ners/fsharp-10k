namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3098 =
    | Foo of Foo3097
    | Bar

[<RequireQualifiedAccess>]
module Foo3098 =
    let foo: Foo3098 = Foo3098.Foo Foo3097.foo

    let tryGetFoo (foo: Foo3098) : Foo3097 option =
        match foo with
        | Foo3098.Foo foo -> Some foo
        | Foo3098.Bar -> None
