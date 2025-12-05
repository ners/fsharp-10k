namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo7602 =
    | Foo of Foo7601
    | Bar

[<RequireQualifiedAccess>]
module Foo7602 =
    let foo: Foo7602 = Foo7602.Foo Foo7601.foo

    let tryGetFoo (foo: Foo7602) : Foo7601 option =
        match foo with
        | Foo7602.Foo foo -> Some foo
        | Foo7602.Bar -> None
