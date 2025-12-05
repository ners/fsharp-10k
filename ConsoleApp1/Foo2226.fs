namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2226 =
    | Foo of Foo2225
    | Bar

[<RequireQualifiedAccess>]
module Foo2226 =
    let foo: Foo2226 = Foo2226.Foo Foo2225.foo

    let tryGetFoo (foo: Foo2226) : Foo2225 option =
        match foo with
        | Foo2226.Foo foo -> Some foo
        | Foo2226.Bar -> None
