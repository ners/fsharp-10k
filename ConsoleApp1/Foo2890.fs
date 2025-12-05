namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2890 =
    | Foo of Foo2889
    | Bar

[<RequireQualifiedAccess>]
module Foo2890 =
    let foo: Foo2890 = Foo2890.Foo Foo2889.foo

    let tryGetFoo (foo: Foo2890) : Foo2889 option =
        match foo with
        | Foo2890.Foo foo -> Some foo
        | Foo2890.Bar -> None
