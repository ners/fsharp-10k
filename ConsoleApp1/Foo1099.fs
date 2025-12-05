namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1099 =
    | Foo of Foo1098
    | Bar

[<RequireQualifiedAccess>]
module Foo1099 =
    let foo: Foo1099 = Foo1099.Foo Foo1098.foo

    let tryGetFoo (foo: Foo1099) : Foo1098 option =
        match foo with
        | Foo1099.Foo foo -> Some foo
        | Foo1099.Bar -> None
