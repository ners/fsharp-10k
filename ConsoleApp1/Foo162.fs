namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo162 =
    | Foo of Foo161
    | Bar

[<RequireQualifiedAccess>]
module Foo162 =
    let foo: Foo162 = Foo162.Foo Foo161.foo

    let tryGetFoo (foo: Foo162) : Foo161 option =
        match foo with
        | Foo162.Foo foo -> Some foo
        | Foo162.Bar -> None
