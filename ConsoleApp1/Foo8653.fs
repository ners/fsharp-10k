namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8653 = Foo of Foo8652 | Bar

[<RequireQualifiedAccess>]
module Foo8653 =
    let foo: Foo8653 = Foo8653.Foo Foo8652.foo
