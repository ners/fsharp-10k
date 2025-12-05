namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8794 =
    | Foo of Foo8793
    | Bar

[<RequireQualifiedAccess>]
module Foo8794 =
    let foo: Foo8794 = Foo8794.Foo Foo8793.foo

    let tryGetFoo (foo: Foo8794) : Foo8793 option =
        match foo with
        | Foo8794.Foo foo -> Some foo
        | Foo8794.Bar -> None
