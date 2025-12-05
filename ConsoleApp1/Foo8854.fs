namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8854 =
    | Foo of Foo8853
    | Bar

[<RequireQualifiedAccess>]
module Foo8854 =
    let foo: Foo8854 = Foo8854.Foo Foo8853.foo

    let tryGetFoo (foo: Foo8854) : Foo8853 option =
        match foo with
        | Foo8854.Foo foo -> Some foo
        | Foo8854.Bar -> None
