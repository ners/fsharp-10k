namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo888 =
    | Foo of Foo887
    | Bar

[<RequireQualifiedAccess>]
module Foo888 =
    let foo: Foo888 = Foo888.Foo Foo887.foo

    let tryGetFoo (foo: Foo888) : Foo887 option =
        match foo with
        | Foo888.Foo foo -> Some foo
        | Foo888.Bar -> None
