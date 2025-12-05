namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6896 =
    | Foo of Foo6895
    | Bar

[<RequireQualifiedAccess>]
module Foo6896 =
    let foo: Foo6896 = Foo6896.Foo Foo6895.foo

    let tryGetFoo (foo: Foo6896) : Foo6895 option =
        match foo with
        | Foo6896.Foo foo -> Some foo
        | Foo6896.Bar -> None
