namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6078 =
    | Foo of Foo6077
    | Bar

[<RequireQualifiedAccess>]
module Foo6078 =
    let foo: Foo6078 = Foo6078.Foo Foo6077.foo

    let tryGetFoo (foo: Foo6078) : Foo6077 option =
        match foo with
        | Foo6078.Foo foo -> Some foo
        | Foo6078.Bar -> None
