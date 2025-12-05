namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1929 =
    | Foo of Foo1928
    | Bar

[<RequireQualifiedAccess>]
module Foo1929 =
    let foo: Foo1929 = Foo1929.Foo Foo1928.foo

    let tryGetFoo (foo: Foo1929) : Foo1928 option =
        match foo with
        | Foo1929.Foo foo -> Some foo
        | Foo1929.Bar -> None
