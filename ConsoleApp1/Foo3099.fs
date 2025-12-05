namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3099 =
    | Foo of Foo3098
    | Bar

[<RequireQualifiedAccess>]
module Foo3099 =
    let foo: Foo3099 = Foo3099.Foo Foo3098.foo

    let tryGetFoo (foo: Foo3099) : Foo3098 option =
        match foo with
        | Foo3099.Foo foo -> Some foo
        | Foo3099.Bar -> None
