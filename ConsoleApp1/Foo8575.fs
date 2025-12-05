namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8575 =
    | Foo of Foo8574
    | Bar

[<RequireQualifiedAccess>]
module Foo8575 =
    let foo: Foo8575 = Foo8575.Foo Foo8574.foo

    let tryGetFoo (foo: Foo8575) : Foo8574 option =
        match foo with
        | Foo8575.Foo foo -> Some foo
        | Foo8575.Bar -> None
