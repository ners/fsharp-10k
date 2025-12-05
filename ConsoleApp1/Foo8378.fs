namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8378 =
    | Foo of Foo8377
    | Bar

[<RequireQualifiedAccess>]
module Foo8378 =
    let foo: Foo8378 = Foo8378.Foo Foo8377.foo

    let tryGetFoo (foo: Foo8378) : Foo8377 option =
        match foo with
        | Foo8378.Foo foo -> Some foo
        | Foo8378.Bar -> None
