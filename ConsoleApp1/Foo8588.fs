namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8588 = Foo of Foo8587 | Bar

[<RequireQualifiedAccess>]
module Foo8588 =
    let foo: Foo8588 = Foo8588.Foo Foo8587.foo
