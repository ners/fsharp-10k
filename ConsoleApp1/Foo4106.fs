namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4106 =
    | Foo of Foo4105
    | Bar

[<RequireQualifiedAccess>]
module Foo4106 =
    let foo: Foo4106 = Foo4106.Foo Foo4105.foo

    let tryGetFoo (foo: Foo4106) : Foo4105 option =
        match foo with
        | Foo4106.Foo foo -> Some foo
        | Foo4106.Bar -> None
