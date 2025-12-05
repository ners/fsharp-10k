namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2416 =
    | Foo of Foo2415
    | Bar

[<RequireQualifiedAccess>]
module Foo2416 =
    let foo: Foo2416 = Foo2416.Foo Foo2415.foo

    let tryGetFoo (foo: Foo2416) : Foo2415 option =
        match foo with
        | Foo2416.Foo foo -> Some foo
        | Foo2416.Bar -> None
