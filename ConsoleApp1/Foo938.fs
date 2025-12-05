namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo938 =
    | Foo of Foo937
    | Bar

[<RequireQualifiedAccess>]
module Foo938 =
    let foo: Foo938 = Foo938.Foo Foo937.foo

    let tryGetFoo (foo: Foo938) : Foo937 option =
        match foo with
        | Foo938.Foo foo -> Some foo
        | Foo938.Bar -> None
