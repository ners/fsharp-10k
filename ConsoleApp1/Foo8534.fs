namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8534 =
    | Foo of Foo8533
    | Bar

[<RequireQualifiedAccess>]
module Foo8534 =
    let foo: Foo8534 = Foo8534.Foo Foo8533.foo

    let tryGetFoo (foo: Foo8534) : Foo8533 option =
        match foo with
        | Foo8534.Foo foo -> Some foo
        | Foo8534.Bar -> None
