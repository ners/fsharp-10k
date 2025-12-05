namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo682 =
    | Foo of Foo681
    | Bar

[<RequireQualifiedAccess>]
module Foo682 =
    let foo: Foo682 = Foo682.Foo Foo681.foo

    let tryGetFoo (foo: Foo682) : Foo681 option =
        match foo with
        | Foo682.Foo foo -> Some foo
        | Foo682.Bar -> None
