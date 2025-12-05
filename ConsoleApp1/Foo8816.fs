namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8816 =
    | Foo of Foo8815
    | Bar

[<RequireQualifiedAccess>]
module Foo8816 =
    let foo: Foo8816 = Foo8816.Foo Foo8815.foo

    let tryGetFoo (foo: Foo8816) : Foo8815 option =
        match foo with
        | Foo8816.Foo foo -> Some foo
        | Foo8816.Bar -> None
