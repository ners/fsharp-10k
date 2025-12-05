namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1869 =
    | Foo of Foo1868
    | Bar

[<RequireQualifiedAccess>]
module Foo1869 =
    let foo: Foo1869 = Foo1869.Foo Foo1868.foo

    let tryGetFoo (foo: Foo1869) : Foo1868 option =
        match foo with
        | Foo1869.Foo foo -> Some foo
        | Foo1869.Bar -> None
