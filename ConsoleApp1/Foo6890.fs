namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6890 =
    | Foo of Foo6889
    | Bar

[<RequireQualifiedAccess>]
module Foo6890 =
    let foo: Foo6890 = Foo6890.Foo Foo6889.foo

    let tryGetFoo (foo: Foo6890) : Foo6889 option =
        match foo with
        | Foo6890.Foo foo -> Some foo
        | Foo6890.Bar -> None
