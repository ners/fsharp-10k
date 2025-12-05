namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1074 =
    | Foo of Foo1073
    | Bar

[<RequireQualifiedAccess>]
module Foo1074 =
    let foo: Foo1074 = Foo1074.Foo Foo1073.foo

    let tryGetFoo (foo: Foo1074) : Foo1073 option =
        match foo with
        | Foo1074.Foo foo -> Some foo
        | Foo1074.Bar -> None
