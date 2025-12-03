namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8568 = Foo of Foo8567 | Bar

[<RequireQualifiedAccess>]
module Foo8568 =
    let foo: Foo8568 = Foo8568.Foo Foo8567.foo
