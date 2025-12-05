namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6346 =
    | Foo of Foo6345
    | Bar

[<RequireQualifiedAccess>]
module Foo6346 =
    let foo: Foo6346 = Foo6346.Foo Foo6345.foo

    let tryGetFoo (foo: Foo6346) : Foo6345 option =
        match foo with
        | Foo6346.Foo foo -> Some foo
        | Foo6346.Bar -> None
