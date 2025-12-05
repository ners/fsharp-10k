namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1163 =
    | Foo of Foo1162
    | Bar

[<RequireQualifiedAccess>]
module Foo1163 =
    let foo: Foo1163 = Foo1163.Foo Foo1162.foo

    let tryGetFoo (foo: Foo1163) : Foo1162 option =
        match foo with
        | Foo1163.Foo foo -> Some foo
        | Foo1163.Bar -> None
