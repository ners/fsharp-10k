namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1250 =
    | Foo of Foo1249
    | Bar

[<RequireQualifiedAccess>]
module Foo1250 =
    let foo: Foo1250 = Foo1250.Foo Foo1249.foo

    let tryGetFoo (foo: Foo1250) : Foo1249 option =
        match foo with
        | Foo1250.Foo foo -> Some foo
        | Foo1250.Bar -> None
