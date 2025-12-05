namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1159 =
    | Foo of Foo1158
    | Bar

[<RequireQualifiedAccess>]
module Foo1159 =
    let foo: Foo1159 = Foo1159.Foo Foo1158.foo

    let tryGetFoo (foo: Foo1159) : Foo1158 option =
        match foo with
        | Foo1159.Foo foo -> Some foo
        | Foo1159.Bar -> None
