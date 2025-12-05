namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1928 =
    | Foo of Foo1927
    | Bar

[<RequireQualifiedAccess>]
module Foo1928 =
    let foo: Foo1928 = Foo1928.Foo Foo1927.foo

    let tryGetFoo (foo: Foo1928) : Foo1927 option =
        match foo with
        | Foo1928.Foo foo -> Some foo
        | Foo1928.Bar -> None
