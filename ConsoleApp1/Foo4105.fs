namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4105 =
    | Foo of Foo4104
    | Bar

[<RequireQualifiedAccess>]
module Foo4105 =
    let foo: Foo4105 = Foo4105.Foo Foo4104.foo

    let tryGetFoo (foo: Foo4105) : Foo4104 option =
        match foo with
        | Foo4105.Foo foo -> Some foo
        | Foo4105.Bar -> None
