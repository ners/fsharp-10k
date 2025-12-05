namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9891 =
    | Foo of Foo9890
    | Bar

[<RequireQualifiedAccess>]
module Foo9891 =
    let foo: Foo9891 = Foo9891.Foo Foo9890.foo

    let tryGetFoo (foo: Foo9891) : Foo9890 option =
        match foo with
        | Foo9891.Foo foo -> Some foo
        | Foo9891.Bar -> None
