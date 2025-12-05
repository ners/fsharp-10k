namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9890 =
    | Foo of Foo9889
    | Bar

[<RequireQualifiedAccess>]
module Foo9890 =
    let foo: Foo9890 = Foo9890.Foo Foo9889.foo

    let tryGetFoo (foo: Foo9890) : Foo9889 option =
        match foo with
        | Foo9890.Foo foo -> Some foo
        | Foo9890.Bar -> None
