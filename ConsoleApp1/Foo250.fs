namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo250 =
    | Foo of Foo249
    | Bar

[<RequireQualifiedAccess>]
module Foo250 =
    let foo: Foo250 = Foo250.Foo Foo249.foo

    let tryGetFoo (foo: Foo250) : Foo249 option =
        match foo with
        | Foo250.Foo foo -> Some foo
        | Foo250.Bar -> None
