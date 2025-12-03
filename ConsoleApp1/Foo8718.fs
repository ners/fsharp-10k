namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8718 = Foo of Foo8717 | Bar

[<RequireQualifiedAccess>]
module Foo8718 =
    let foo: Foo8718 = Foo8718.Foo Foo8717.foo
