namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8571 = Foo of Foo8570 | Bar

[<RequireQualifiedAccess>]
module Foo8571 =
    let foo: Foo8571 = Foo8571.Foo Foo8570.foo
