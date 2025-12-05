namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6723 =
    | Foo of Foo6722
    | Bar

[<RequireQualifiedAccess>]
module Foo6723 =
    let foo: Foo6723 = Foo6723.Foo Foo6722.foo

    let tryGetFoo (foo: Foo6723) : Foo6722 option =
        match foo with
        | Foo6723.Foo foo -> Some foo
        | Foo6723.Bar -> None
