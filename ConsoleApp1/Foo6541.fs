namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6541 =
    | Foo of Foo6540
    | Bar

[<RequireQualifiedAccess>]
module Foo6541 =
    let foo: Foo6541 = Foo6541.Foo Foo6540.foo

    let tryGetFoo (foo: Foo6541) : Foo6540 option =
        match foo with
        | Foo6541.Foo foo -> Some foo
        | Foo6541.Bar -> None
