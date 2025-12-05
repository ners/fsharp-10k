namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8584 =
    | Foo of Foo8583
    | Bar

[<RequireQualifiedAccess>]
module Foo8584 =
    let foo: Foo8584 = Foo8584.Foo Foo8583.foo

    let tryGetFoo (foo: Foo8584) : Foo8583 option =
        match foo with
        | Foo8584.Foo foo -> Some foo
        | Foo8584.Bar -> None
