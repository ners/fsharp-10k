namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9756 =
    | Foo of Foo9755
    | Bar

[<RequireQualifiedAccess>]
module Foo9756 =
    let foo: Foo9756 = Foo9756.Foo Foo9755.foo

    let tryGetFoo (foo: Foo9756) : Foo9755 option =
        match foo with
        | Foo9756.Foo foo -> Some foo
        | Foo9756.Bar -> None
