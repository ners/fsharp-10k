namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1183 =
    | Foo of Foo1182
    | Bar

[<RequireQualifiedAccess>]
module Foo1183 =
    let foo: Foo1183 = Foo1183.Foo Foo1182.foo

    let tryGetFoo (foo: Foo1183) : Foo1182 option =
        match foo with
        | Foo1183.Foo foo -> Some foo
        | Foo1183.Bar -> None
