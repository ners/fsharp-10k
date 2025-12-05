namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo937 =
    | Foo of Foo936
    | Bar

[<RequireQualifiedAccess>]
module Foo937 =
    let foo: Foo937 = Foo937.Foo Foo936.foo

    let tryGetFoo (foo: Foo937) : Foo936 option =
        match foo with
        | Foo937.Foo foo -> Some foo
        | Foo937.Bar -> None
