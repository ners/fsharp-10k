namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6891 =
    | Foo of Foo6890
    | Bar

[<RequireQualifiedAccess>]
module Foo6891 =
    let foo: Foo6891 = Foo6891.Foo Foo6890.foo

    let tryGetFoo (foo: Foo6891) : Foo6890 option =
        match foo with
        | Foo6891.Foo foo -> Some foo
        | Foo6891.Bar -> None
