namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6079 =
    | Foo of Foo6078
    | Bar

[<RequireQualifiedAccess>]
module Foo6079 =
    let foo: Foo6079 = Foo6079.Foo Foo6078.foo

    let tryGetFoo (foo: Foo6079) : Foo6078 option =
        match foo with
        | Foo6079.Foo foo -> Some foo
        | Foo6079.Bar -> None
