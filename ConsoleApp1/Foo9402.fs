namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9402 =
    | Foo of Foo9401
    | Bar

[<RequireQualifiedAccess>]
module Foo9402 =
    let foo: Foo9402 = Foo9402.Foo Foo9401.foo

    let tryGetFoo (foo: Foo9402) : Foo9401 option =
        match foo with
        | Foo9402.Foo foo -> Some foo
        | Foo9402.Bar -> None
