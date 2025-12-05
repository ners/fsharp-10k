namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1073 =
    | Foo of Foo1072
    | Bar

[<RequireQualifiedAccess>]
module Foo1073 =
    let foo: Foo1073 = Foo1073.Foo Foo1072.foo

    let tryGetFoo (foo: Foo1073) : Foo1072 option =
        match foo with
        | Foo1073.Foo foo -> Some foo
        | Foo1073.Bar -> None
