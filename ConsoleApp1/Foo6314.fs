namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6314 =
    | Foo of Foo6313
    | Bar

[<RequireQualifiedAccess>]
module Foo6314 =
    let foo: Foo6314 = Foo6314.Foo Foo6313.foo

    let tryGetFoo (foo: Foo6314) : Foo6313 option =
        match foo with
        | Foo6314.Foo foo -> Some foo
        | Foo6314.Bar -> None
