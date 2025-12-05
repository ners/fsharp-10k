namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1912 =
    | Foo of Foo1911
    | Bar

[<RequireQualifiedAccess>]
module Foo1912 =
    let foo: Foo1912 = Foo1912.Foo Foo1911.foo

    let tryGetFoo (foo: Foo1912) : Foo1911 option =
        match foo with
        | Foo1912.Foo foo -> Some foo
        | Foo1912.Bar -> None
