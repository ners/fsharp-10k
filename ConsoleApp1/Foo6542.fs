namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6542 =
    | Foo of Foo6541
    | Bar

[<RequireQualifiedAccess>]
module Foo6542 =
    let foo: Foo6542 = Foo6542.Foo Foo6541.foo

    let tryGetFoo (foo: Foo6542) : Foo6541 option =
        match foo with
        | Foo6542.Foo foo -> Some foo
        | Foo6542.Bar -> None
