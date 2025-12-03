namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8611 = Foo of Foo8610 | Bar

[<RequireQualifiedAccess>]
module Foo8611 =
    let foo: Foo8611 = Foo8611.Foo Foo8610.foo
