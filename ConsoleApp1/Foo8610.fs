namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8610 = Foo of Foo8609 | Bar

[<RequireQualifiedAccess>]
module Foo8610 =
    let foo: Foo8610 = Foo8610.Foo Foo8609.foo
