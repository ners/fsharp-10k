namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6239 =
    | Foo of Foo6238
    | Bar

[<RequireQualifiedAccess>]
module Foo6239 =
    let foo: Foo6239 = Foo6239.Foo Foo6238.foo

    let tryGetFoo (foo: Foo6239) : Foo6238 option =
        match foo with
        | Foo6239.Foo foo -> Some foo
        | Foo6239.Bar -> None
