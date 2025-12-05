namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8614 =
    | Foo of Foo8613
    | Bar

[<RequireQualifiedAccess>]
module Foo8614 =
    let foo: Foo8614 = Foo8614.Foo Foo8613.foo

    let tryGetFoo (foo: Foo8614) : Foo8613 option =
        match foo with
        | Foo8614.Foo foo -> Some foo
        | Foo8614.Bar -> None
