namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6347 =
    | Foo of Foo6346
    | Bar

[<RequireQualifiedAccess>]
module Foo6347 =
    let foo: Foo6347 = Foo6347.Foo Foo6346.foo

    let tryGetFoo (foo: Foo6347) : Foo6346 option =
        match foo with
        | Foo6347.Foo foo -> Some foo
        | Foo6347.Bar -> None
