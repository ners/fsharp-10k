namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2338 =
    | Foo of Foo2337
    | Bar

[<RequireQualifiedAccess>]
module Foo2338 =
    let foo: Foo2338 = Foo2338.Foo Foo2337.foo

    let tryGetFoo (foo: Foo2338) : Foo2337 option =
        match foo with
        | Foo2338.Foo foo -> Some foo
        | Foo2338.Bar -> None
