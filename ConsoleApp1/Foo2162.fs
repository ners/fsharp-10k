namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2162 =
    | Foo of Foo2161
    | Bar

[<RequireQualifiedAccess>]
module Foo2162 =
    let foo: Foo2162 = Foo2162.Foo Foo2161.foo

    let tryGetFoo (foo: Foo2162) : Foo2161 option =
        match foo with
        | Foo2162.Foo foo -> Some foo
        | Foo2162.Bar -> None
