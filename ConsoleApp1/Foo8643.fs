namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8643 =
    | Foo of Foo8642
    | Bar

[<RequireQualifiedAccess>]
module Foo8643 =
    let foo: Foo8643 = Foo8643.Foo Foo8642.foo

    let tryGetFoo (foo: Foo8643) : Foo8642 option =
        match foo with
        | Foo8643.Foo foo -> Some foo
        | Foo8643.Bar -> None
