namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1872 =
    | Foo of Foo1871
    | Bar

[<RequireQualifiedAccess>]
module Foo1872 =
    let foo: Foo1872 = Foo1872.Foo Foo1871.foo

    let tryGetFoo (foo: Foo1872) : Foo1871 option =
        match foo with
        | Foo1872.Foo foo -> Some foo
        | Foo1872.Bar -> None
